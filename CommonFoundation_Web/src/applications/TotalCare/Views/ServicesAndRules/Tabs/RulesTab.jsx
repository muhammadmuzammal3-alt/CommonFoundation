import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import RuleModal from "./Modal/RuleModal";
import { servicesAndRulesActions } from "../../../Redux/Actions";
import { allSharedComponents, headerTitle } from "../../../../../shared";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../../system";

//You can extract any shared component needed from here.
const { Protect, DragableModal, ReactTableWithoutPagination } =
  allSharedComponents;

const defaultFormState = {
  ruleName: "",
  description: "",
  messageRelation: null,
  messageCategories: null,
};

const RulesTab = (props) => {
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);
  const [formModel, setFormModel] = useState(defaultFormState);
  const [values, setValues] = useState([]);

  const TableConfiguration = {
    actionColumn: true,
    edit: true,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const tableHeaders = [
    {
      id: "name",
      Header: "service_rule_name",
      accessor: "name",
    },
    {
      id: "appliedCategories",
      Header: "service_rule_applied_categories",
      accessor: "appliedCategories",
    },
    {
      id: "appliedMessages",
      Header: "service_rule_applied_messages",
      accessor: "appliedMessages",
    },
  ];

  const toggle = () => {
    setModal(!modal);
    setFormModel(defaultFormState);
    props.setAssociatedGlobalMessages([]);
  };

  const getColumnData = (data, action) => {
    let object = props.formState;

    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      let remainingData = values.filter((x) => x.id !== data.id);
      setValues(remainingData);

      let updatedData = object.servicesRules.filter((x) => x.id !== data.id);
      object.servicesRules = [...updatedData];
      props.setFormState({ ...object });
    }
    if (action === GLOBAL_TABLE_ACTIONS.EDIT) {
      setFormModel(data);
      props.setAssociatedGlobalMessages(data.messages);
      setModal(true);
    }
  };

  useEffect(() => {
    let value = [];
    let isDisabled = false;
    props.model.disabled && (isDisabled = true);

    if (props.formState.servicesRules) {
      // eslint-disable-next-line
      props.formState.servicesRules.map((i) => {
        value = [
          ...value,
          {
            ...i,
            id: i.id,
            name: i.ruleName,
            appliedMessages: i.messages.length,
            appliedCategories: i.messageCategories.length,
            disabled: isDisabled,
          },
        ];
      });
      setValues(value);
    }
    // eslint-disable-next-line
  }, [props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
            <div className="row m-0">
              <div className="col p-0">
                <ButtonGroup className="pull-right">
                  <Protect
                    itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                    itemName="btn_addRules"
                  >
                    <Button
                      color="success"
                      disabled={props.model.disabled}
                      onClick={() => {
                        toggle(true);
                      }}
                    >
                      <i className="fa  fa-plus" />
                    </Button>
                  </Protect>
                </ButtonGroup>
              </div>
            </div>
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.TABLE}
              itemName="grid_rules"
            >
              <ReactTableWithoutPagination
                disabled={props.model.disabled}
                getData={getColumnData}
                columns={[...tableHeaders]}
                data={[...values]}
                tableConfiguration={TableConfiguration}
                itemName="btn_addRules"
              />
            </Protect>
          </div>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            <Button
              type="submit"
              color="success"
              className="icon icon--right btn btn-next btn-success btn-sm pull-right"
              onClick={props.nextTab}
              disabled={props.model.disabled}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          </div>
        </Col>
      </Row>
      <DragableModal
        classHandle="handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={headerTitle(
          "rules",
          formModel.ruleName,
          formModel.id,
          formModel.disabled
        )}
      >
        <RuleModal formModel={formModel} toggle={toggle} />
      </DragableModal>
    </Container>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  formState: state.servicesAndRules.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setAssociatedGlobalMessages: (data) =>
    dispatch(servicesAndRulesActions.setAssociatedGlobalMessages(data)),
  setFormState: (data) => dispatch(servicesAndRulesActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(RulesTab);
