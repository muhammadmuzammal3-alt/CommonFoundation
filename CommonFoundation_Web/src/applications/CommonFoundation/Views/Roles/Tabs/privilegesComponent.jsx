import React, { useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Container, Button, Input } from "reactstrap";
import {
  SCREEN_PRIVILIDGES,
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
} from "../../../../../system";
import ChangeColumnsModal from "./Columns";
import ScreenElements from "./ScreenElements";
import { roleConstants } from "../../../Constants";
import { allSharedComponents } from "../../../../../shared";
import { roleActions, systemActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { Protect, DragableModal } = allSharedComponents;

const { COMPONENT_NAME, ROLE_SCREEN } = roleConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

const PrivilegesComponent = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const { formFieldList, setFormFieldList } = props;

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [columnsModal, setColumnsModal] = useState(false);
  const toggleColumnsModal = () => {
    setColumnsModal(!columnsModal);
  };

  const [modal, setModal] = useState(false);
  const toggleModal = () => {
    setModal(!modal);
  };
  const [screenId, setScreenId] = useState(0);

  const handleScreenPriviligesSubmit = () => {
    const dataToSend = [];
    formFieldList.forEach((x) => {
      const obj = {};
      obj.screenPriviliges = +(x.privilige || SCREEN_PRIVILIDGES.NONE);
      obj.roleId = props.roleId;
      obj.screenId = +(x.screenId || 0);
      dataToSend.push(obj);
    });
    props.addScreenToRoles(props.roleId, dataToSend);
  };

  const handleScreenPrivChange = (e, index) => {
    const { value } = e.target;
    const list = [...formFieldList];
    list[index].privilige = value;
    setFormFieldList(list);
  };

  const onClickElementButton = (id) => {
    props.resetAllScreenElementsItems();
    props.resetElementsItemsByScreenId();
    props.getAllScreenElementsItems(id);

    setModal(true);
    setScreenId(id);
  };

  const onClickColumnsButton = (id) => {
    props.resetColumnsByScreenId();
    props.getAllColumnsByScreenId(props.roleId, id);

    toggleColumnsModal();
    setScreenId(id);
  };

  return (
    <Container>
      <div className="outer-div  ">
        {formFieldList.map((x, i) => {
          return x.applicationId === props.applicationId ? (
            <div key={x.screenName + i} className="mt-2">
              {
                // eslint-disable-next-line no-nested-ternary
                x.screenId ? (
                  <div className="row mr-0 mbSmallScreen">
                    <div className="col-lg-3 marginSmallScreen mx-auto">
                      <span
                        className="font-weight-bold"
                        htmlFor={`screenName${i}`}
                      >
                        {t(x.screenName)}
                      </span>
                    </div>
                    <div className="col-lg-3 mx-auto marginSmallScreen">
                      <Protect
                        itemType={SCREEN_ELEMENT_TYPES.FIELD}
                        itemName="field_screen"
                      >
                        <Input
                          type="select"
                          name={`select${i}`}
                          onChange={(e) => handleScreenPrivChange(e, i)}
                          value={x.privilige}
                          className="react-select theme-light react-select__control mb-2"
                          disabled={props.model.disabled}
                        >
                          <option value={SCREEN_PRIVILIDGES.NONE}>
                            {t("none")}
                          </option>
                          <option value={SCREEN_PRIVILIDGES.ADMIN}>
                            {t("admin")}
                          </option>
                          <option value={SCREEN_PRIVILIDGES.CUSTOM}>
                            {t("custom")}
                          </option>
                        </Input>
                      </Protect>
                    </div>
                    <div className="col-lg-3 mb-3 marginSmallScreen">
                      <Protect
                        itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                        itemName="btn_screen_element"
                      >
                        <Button
                          disabled={
                            // eslint-disable-next-line eqeqeq
                            x.privilige != SCREEN_PRIVILIDGES.CUSTOM
                          }
                          color="success"
                          type="button"
                          size="sm"
                          className="submit-button mr-2"
                          onClick={() => {
                            onClickElementButton(x.screenId);
                          }}
                        >
                          {t("elements")}
                        </Button>
                      </Protect>
                    </div>
                    <div className="col-lg-3 marginSmallScreen">
                      <Protect
                        itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                        itemName="btn_screen_column"
                      >
                        <Button
                          disabled={
                            // eslint-disable-next-line eqeqeq
                            x.privilige != SCREEN_PRIVILIDGES.CUSTOM
                          }
                          color="success"
                          type="button"
                          size="sm"
                          className="submit-button"
                          onClick={() => {
                            onClickColumnsButton(x.screenId);
                          }}
                        >
                          {t("columns")}
                        </Button>
                      </Protect>
                    </div>
                  </div>
                ) : spinner(ROLE_SCREEN + RETRIEVE_All) > -1 ? (
                  <div className="text-center submit-button">
                    <div className="spinner">
                      <LoadingIcon />
                    </div>
                  </div>
                ) : (
                  `${t("no_configured_screen")}, ${t("plz_contact_admin")}`
                )
              }
            </div>
          ) : (
            ""
          );
        })}
      </div>

      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={toggleModal}
        modal={modal}
        headerTitle={t("elements")}
      >
        <ScreenElements
          screenId={screenId}
          setModal={setModal}
          handleScreenPriviligesSubmit={handleScreenPriviligesSubmit}
          {...props}
        />
      </DragableModal>
      <ChangeColumnsModal
        screenId={screenId}
        columnsModal={columnsModal}
        toggleColumnsModal={toggleColumnsModal}
        handleScreenPriviligesSubmit={handleScreenPriviligesSubmit}
        {...props}
      />
    </Container>
  );
};

const mapStateToProps = (state) => ({
  roleId: state.role.roleId,
  spinnerActions: state.system.spinnerActions,
  allScreens: state.role.allScreenItems,
  roleScreens: state.role.roleScreenItems,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) => dispatch(roleActions.addItem(data, gridState)),
  addScreenToRoles: (id, data) =>
    dispatch(roleActions.addScreenToRoles(id, data)),
  updateItem: (id, data, gridState) =>
    dispatch(roleActions.updateItem(id, data, gridState)),
  getAllScreenElementsItems: (id) =>
    dispatch(roleActions.getAllScreenElementsItems(id)),
  resetAllScreenElementsItems: () =>
    dispatch(roleActions.resetAllScreenElementsItems()),
  getElementsItemsByScreenId: (rId, sId) =>
    dispatch(roleActions.getElementsItemsByScreenId(rId, sId)),
  resetElementsItemsByScreenId: () =>
    dispatch(roleActions.resetElementsItemsByScreenId()),
  getAllColumnsByScreenId: (rId, sId) =>
    dispatch(roleActions.getAllColumnsByScreenId(rId, sId)),
  resetColumnsByScreenId: () => dispatch(roleActions.resetColumnsByScreenId()),
  isModalFormVisible: (flag) =>
    dispatch(systemActions.isModalFormVisible(flag)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(PrivilegesComponent);
