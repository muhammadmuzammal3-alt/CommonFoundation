import React, { useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Container, Row, Col, Button } from "reactstrap";
import LoadingIcon from "mdi-react/LoadingIcon";
import { roleConstants } from "../../../Constants";
import { roleActions } from "../../../Redux/Actions";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { allSharedComponents } from "../../../../../shared";

//You can extract any shared component needed from here.
const { Protect, DragableModal } = allSharedComponents;

const { COMPONENT_NAME, ROLE_COLUMNS_PRIVILIGES } = roleConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

let items = [];
let columnPreferences = [];

const ChangeColumnsModal = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const VisibleColumns = (e) => {
    // current array of options
    const options = columnPreferences;
    let index;

    if (e.target.checked) {
      index = options.indexOf(e.target.value);
      if (index === -1) {
        options.push(e.target.value);
      }
    } else {
      index = options.indexOf(e.target.value);
      if (index !== -1) {
        options.splice(index, 1);
      }
    }
    columnPreferences = options;
  };

  const setColumnPreference = () => {
    if (items.length > 0) {
      const columnIdsToSend = [];

      items.forEach((column) => {
        if (columnPreferences.includes(column.columnName)) {
          columnIdsToSend.push(column.columnId);
        }
      });
      const preferencesToSend = {
        roleId: props.roleId,
        columnIds: columnIdsToSend,
        screenId: props.screenId,
      };
      props.addColumnsPriviligesToRole(preferencesToSend);
      props.toggleColumnsModal();
    }
  };

  useEffect(() => {
    let screenColumnNames = [];
    let screenItems = [];
    //eslint-disable-next-line
    props.allColumnsByScreenId.map((column) => {
      if (column.allowed === true) {
        screenColumnNames.push(column.columnName);
      }
      screenItems.push(column);
    });
    items = screenItems;
    columnPreferences = screenColumnNames;
  }, [props.allColumnsByScreenId]);

  return (
    <React.Fragment>
      <DragableModal
        classHandle="handleDrag"
        size="lg"
        toggle={(flag) => {
          return props.toggleColumnsModal(flag);
        }}
        modal={props.columnsModal}
        headerTitle={t("columns")}
      >
        <Container>
          <Row>
            <Col>
              <div className="form-height-without-tabs scrollable">
                {items.length > 0 ? (
                  items.map((item) => {
                    const value = columnPreferences.includes(item.columnName);
                    return (
                      <div key={item.columnName} className="dragHandle-setting">
                        <input
                          type="checkbox"
                          value={item.columnName}
                          defaultChecked={value}
                          disabled={props.model.disabled}
                          onChange={(event) => {
                            VisibleColumns(event);
                          }}
                        />
                        {"   "}
                        <span>{item.columnName}</span>
                      </div>
                    );
                  })
                ) : (
                  <h3 className="text-center">{t("No Columns To Show.")}</h3>
                )}
              </div>
              <hr />
              {spinner(ROLE_COLUMNS_PRIVILIGES + RETRIEVE_All) > -1 ? (
                <div className="text-center submit-button">
                  <div className="spinner">
                    <LoadingIcon />
                  </div>
                </div>
              ) : (
                <Protect
                  itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                  itemName="btn_screen_column_submit"
                >
                  <Button
                    type="button"
                    color="success"
                    className="submit-button"
                    disabled={props.model.disabled}
                    onClick={() => {
                      setColumnPreference();
                    }}
                  >
                    {t("submit")}
                  </Button>
                </Protect>
              )}
            </Col>
          </Row>
        </Container>
      </DragableModal>
    </React.Fragment>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  roleId: state.role.roleId,
  spinnerActions: state.system.spinnerActions,
  allColumnsByScreenId: state.role.allColumnsByScreenId,
});

const mapDispatchToProps = (dispatch) => ({
  addColumnsPriviligesToRole: (data) =>
    dispatch(roleActions.addColumnsPriviligesToRole(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ChangeColumnsModal);
